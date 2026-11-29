using System.Collections;
using System.Collections.Generic;
using NewSafetyHelp.CustomCampaignSystem.Modifier.Data;
using UnityEngine;
using UnityEngine.UI;

namespace NewSafetyHelp.CustomCampaignSystem.Hint
{
    public class HintAnimatedImage : MonoBehaviour
    {
        public List<Sprite> animatedSprites;
        public Image hintImageComponent;

        private void OnEnable()
        {
            StartCoroutine(StartAnimation());
        }

        private IEnumerator StartAnimation()
        {
            if (animatedSprites != null && animatedSprites.Count > 0)
            {
                (bool foundModifier, VariableChanged<float> value) animatedHintImageTimeScale =
                    CustomCampaignGlobal.GetActiveModifierValue(c => c.AnimatedHintImageInverseTimeScale,
                        vCs => vCs.HasChanged);

                float timeScale = 1.0f;

                if (animatedHintImageTimeScale.foundModifier)
                {
                    timeScale = animatedHintImageTimeScale.value.Data;
                }

                int animationIndex = 0;
                bool animationDirection = false;

                while (true)
                {
                    hintImageComponent.sprite = animatedSprites[animationIndex];
                    yield return new WaitForSeconds((1f / animatedSprites.Count) * timeScale);

                    if (!animationDirection)
                    {
                        animationIndex++;
                    }
                    else
                    {
                        animationIndex--;
                    }

                    if (animationIndex >= animatedSprites.Count)
                    {
                        animationDirection = true;
                        animationIndex = animatedSprites.Count - 1;
                    }
                    else if (animationIndex < 0)
                    {
                        animationDirection = false;
                        animationIndex = 0;
                    }
                }
            }
            else
            {
                hintImageComponent.sprite = GameObject.Find("MainCanvas/Panel").transform.GetChild(12)
                    .GetChild(0).GetComponent<Image>().sprite;
            }
        }
    }
}
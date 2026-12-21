using UnityEngine;

public partial class LumenGame
{
    Animator heroAnimator;
    float heroPivotOffset;

    // The visual child keeps the feet aligned while the rigidbody stays centered.
    void SetUpHeroAnimator()
    {
        var visual = new GameObject("Hero visuals");
        visual.transform.SetParent(hero.transform, false);
        heroSR = visual.AddComponent<SpriteRenderer>();
        heroSR.sortingOrder = 10;
        heroSR.sprite = heroIdle[0];

        heroAnimator = visual.AddComponent<Animator>();
        heroAnimator.runtimeAnimatorController =
            Resources.Load<RuntimeAnimatorController>("Lumen/Assignment/" + SelectedHero.Id);
        heroPivotOffset = heroIdle[0].rect.height / heroIdle[0].pixelsPerUnit * .34f;
        heroAnimator.enabled = false;
    }

    void AnimateFrame()
    {
        float speed = Mathf.Abs(body.linearVelocity.x);
        Sprite specialPose = null;
        if (iframes > 1.2f) specialPose = heroHurt;
        else if (onLadder) specialPose = heroClimb[climbInput == 0 ? 0 : (int)(clock * 10) % 4];
        else if (skillTime > 0) specialPose = heroSkill;
        else if (!grounded) specialPose = body.linearVelocity.y > .05f ? heroAir : heroFall;

        bool locomotion = !specialPose && heroAnimator.runtimeAnimatorController;
        heroAnimator.enabled = locomotion;
        heroSR.transform.localPosition = locomotion ? Vector3.down * heroPivotOffset : Vector3.zero;
        if (locomotion) heroAnimator.SetFloat("Speed", speed);
        else heroSR.sprite = specialPose ? specialPose :
            speed > .35f ? heroFrames[(int)(clock * 10) % heroFrames.Length] : heroIdle[(int)(clock * 2) % heroIdle.Length];

        heroSR.flipX = facing < 0;
        heroSR.enabled = iframes == 0 || (int)(clock * 14) % 2 == 0;

        foreach (var enemy in enemies)
            if (enemy.body.gameObject.activeSelf)
                enemy.sr.sprite = slimes[(int)(clock * 7) % 2];
    }
}

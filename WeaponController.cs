using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public Animator animator;
    public AnimatorOverrideController kiemGoOverride;
    public AnimatorOverrideController kiemDaOverride;
    public AnimatorOverrideController kiemNhomOverride;

    public GameObject kiemGo;    // GameObject của kiếm gỗ
    public GameObject kiemDa;    // GameObject của kiếm đá
    public GameObject kiemNhom;  // GameObject của kiếm nhôm

    public enum WeaponType { None, KiemGo, KiemDa, KiemNhom }
    private WeaponType currentWeapon;

    // Trang bị vũ khí dựa trên WeaponType
    public void EquipWeapon(WeaponType weapon)
    {
        currentWeapon = weapon;

        // Tắt tất cả các vũ khí
        kiemGo.SetActive(false);
        kiemDa.SetActive(false);
        kiemNhom.SetActive(false);

        // Cập nhật Animator cho vũ khí và bật đối tượng vũ khí
        switch (weapon)
        {
            case WeaponType.KiemGo:
                animator.runtimeAnimatorController = kiemGoOverride;
                kiemGo.SetActive(true);  // Bật kiếm gỗ
                break;
            case WeaponType.KiemDa:
                animator.runtimeAnimatorController = kiemDaOverride;
                kiemDa.SetActive(true);  // Bật kiếm đá
                break;
            case WeaponType.KiemNhom:
                animator.runtimeAnimatorController = kiemNhomOverride;
                kiemNhom.SetActive(true);  // Bật kiếm nhôm
                break;
            case WeaponType.None:
                animator.runtimeAnimatorController = null;  // Không có vũ khí nào, tắt animation
                break;
        }
    }
}

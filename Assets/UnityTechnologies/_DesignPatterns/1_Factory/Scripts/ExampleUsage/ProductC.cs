using DesignPatterns.Factory;
using UnityEngine;
namespace DesignPatterns.Factory
{
    public class ProductC : MonoBehaviour, IProduct
    {
        [SerializeField] 
        private string m_ProductName = "ProductC";
        public string ProductName { get => m_ProductName; set => m_ProductName = value; }
        public void Initialize()
        {
            gameObject.name = m_ProductName;
            var ren = GetComponent<Renderer>();
            if (ren != null)
            {
                ren.material.color = new Color(Random.value, Random.value, Random.value);
            }
        }
        // void Update()
        // {
        //     transform.Rotate(Vector3.up * Time.deltaTime * 100);
        // }
    }
}

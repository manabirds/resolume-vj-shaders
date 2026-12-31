/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sculptural sheets of molten chrome fold densely beneath analytical softbox reflections, tracing crisp iridescent thin-film rims along sweeping glossy ridges and taut meniscus valleys.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1,
      "MAX": 8
    },
    {
      "NAME": "uSpec",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uIridescence",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0,
      "MAX": 2
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 p = uv * uScale;
    float h = sin(p.x + t) * cos(p.y - t) + 0.5 * sin(p.x * 2.0 - p.y * 2.0 + t * 1.5);
    h += audioMed * 0.3 * sin(length(p) * 4.0 - t * 3.0);
    
    // Analytical gradient normal
    float eps = 0.01;
    float hX = sin(p.x + eps + t) * cos(p.y - t) + 0.5 * sin((p.x + eps) * 2.0 - p.y * 2.0 + t * 1.5);
    float hY = sin(p.x + t) * cos(p.y - eps - t) + 0.5 * sin(p.x * 2.0 - (p.y - eps) * 2.0 + t * 1.5);
    vec3 normal = normalize(vec3(-(hX - h5) / eps, -(hY - h) / eps, 0.4));
    
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 0.8));
    float ndl = max(dot(normal, lightDir), 0.0);
    float spec = pow(ndl, 16.0) * uSpec;
    
    // Iridescent thin-film sheen
    vec3 irid = 0.5 + 0.5 * cos(6.28318 * (normal.z * uIridescence + vec3(0.0, 0.33, 0.67)));
    
    vec3 col = irid * (ndl * 0.7 + 0.3) + vec3(spec);
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}

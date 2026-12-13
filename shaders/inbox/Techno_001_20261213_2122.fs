/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Techno"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "gridScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "depthSpeed",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "laserWidth",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.01,
      "MAX": 0.2
    },
    {
      "NAME": "laserColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 1.0, 0.9, 1.0]
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    // Safe center ray path (keep center open)
    float r = length(uv);
    float tunnelZ = mod(TIME * depthSpeed, 8.0);
    
    vec2 p = uv / (r + 0.2);
    vec2 id = floor(p * gridScale);
    vec2 f = fract(p * gridScale) - 0.5;
    
    // Brutalist monolithic structures
    float d = min(abs(f.x), abs(f.y));
    float structure = smoothstep(0.1 + laserWidth, 0.1, d);
    
    // Metallic panel shading with normal lighting approximation
    vec3 normal = normalize(vec3(f, 0.5));
    vec3 lightDir = normalize(vec3(tCircle, 0.8));
    float diff = max(dot(normal, lightDir), 0.2);
    
    vec3 gunmetal = vec3(0.15, 0.18, 0.22) * diff;
    
    // Neon laser accents on edges
    float edgeGlow = smoothstep(0.15, 0.05, d) - structure;
    vec3 neon = laserColor.rgb * edgeGlow * (1.5 + audioHigh * 2.0);
    
    vec3 col = gunmetal + neon;
    
    // Center vignette & depth framing
    float centerMask = smoothstep(0.1, 0.8, r);
    col *= mix(0.5, 1.0, centerMask);
    
    col *= glowIntensity * (1.0 + audioBass * 0.3);
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}

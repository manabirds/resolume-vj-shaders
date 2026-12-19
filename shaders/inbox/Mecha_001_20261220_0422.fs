/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uGearScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uCoreGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uMetallic",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
const float PI = 3.14159265359;

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (2.0 * PI / 8.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Plasma Core
    float core = 0.15 / (r + 0.05);
    core *= (0.8 + 0.2 * sin(t * 4.0 + a * 6.0));
    
    // Gears and Turbine
    vec2 uvGear = uv * rot(t * 0.5);
    float teeth = sin(atan(uvGear.y, uvGear.x) * 16.0);
    float gearMask = smoothstep(0.3, 0.32, r) - smoothstep(0.48, 0.5, r);
    float gearPattern = gearMask * (0.5 + 0.5 * teeth);
    
    // Outer Ring Reticle
    vec2 uvRing = uv * rot(-t * 0.3);
    float ringAngle = atan(uvRing.y, uvRing.x);
    float reticle = step(0.7, r) * step(r, 0.75) * step(0.2, sin(ringAngle * 8.0 + t * 2.0));
    
    // Metallic Normal Simulation
    vec2 normal2d = normalize(uv);
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.7));
    float spec = pow(max(dot(vec3(normal2d, 0.2), lightDir), 0.0), 16.0) * uMetallic;
    
    vec3 baseColor = vec3(0.1, 0.7, 1.0);
    if (hueShift > 0.1) {
        baseColor = vec3(0.9, 0.2, 0.4);
    }
    
    vec3 col = vec3(0.0);
    col += baseColor * core * uCoreGlow;
    col += vec3(0.4, 0.5, 0.6) * gearPattern * (1.0 + spec);
    col += vec3(0.2, 1.0, 0.8) * reticle * 1.5;
    
    // Rim Light
    float rim = pow(r, 3.0) * 0.5;
    col += baseColor * rim;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "coreSize",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 1.0, 0.5, 1.0]
    },
    {
      "NAME": "secondaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.4, 1.0, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float gear1 = sin(a * 12.0 + t) * 0.05;
    float gearMask1 = smoothstep(coreSize + 0.1 + gear1, coreSize + 0.08 + gear1, r) - smoothstep(coreSize, coreSize - 0.02, r);
    
    float gear2 = cos(a * 16.0 - t * 1.5) * 0.04;
    float gearMask2 = smoothstep(coreSize * 0.7 + gear2, coreSize * 0.7 - gear2, r) - smoothstep(coreSize * 0.5, coreSize * 0.48, r);
    
    float coreGlow = 0.05 / (r * r + 0.01) * (0.5 + 0.5 * sin(t * 2.0));
    coreGlow *= (1.0 + audioBass * 1.5);
    
    vec3 col = vec3(0.0);
    col += primaryColor.rgb * gearMask1 * 1.5;
    col += secondaryColor.rgb * gearMask2 * 1.5;
    col += hsv2rgb(vec3(hueShift, 0.8, 1.0)) * coreGlow;
    
    col *= glowIntensity;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

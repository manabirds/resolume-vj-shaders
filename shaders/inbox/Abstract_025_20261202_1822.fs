/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant Neon Plasma Vortex",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "vortexTwist",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 0.5,
      "MAX": 8.0
    },
    {
      "NAME": "colorSaturation",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.3,
      "MAX": 3.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float noise(vec2 p) {
    return sin(p.x) * sin(p.y);
}

float fbm(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for(int i = 0; i < 4; i++) {
        f += w * (sin(p.x) + cos(p.y));
        p = p * 2.02 + vec2(1.7, 2.3);
        w *= 0.5;
    }
    return f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    float t = TIME * speed;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Domain warping vortex
    a += sin(r * vortexTwist - t) * 0.8;
    vec2 warpedUV = vec2(cos(a), sin(a)) * r;
    
    float q = fbm(warpedUV * 3.0 + vec2(t * 0.5, -t * 0.3));
    float d = fbm(warpedUV * 5.0 + vec2(q + t * 0.2, q - t * 0.4));
    
    float intensity = pow(abs(d), 1.5) * glowIntensity;
    intensity *= smoothstep(1.5, 0.1, r); // Radial vignette for deep background
    
    float hue = fract(a / 6.28318 + r * 0.3 + hueShift + t * 0.05);
    vec3 baseColor = hsv2rgb(vec3(hue, clamp(colorSaturation, 0.0, 1.0), 1.0));
    
    vec3 finalColor = baseColor * intensity;
    // Soft highlight compression to avoid harsh whiteouts
    finalColor = finalColor / (1.0 + finalColor);
    
    gl_FragColor = vec4(finalColor, 1.0);
}
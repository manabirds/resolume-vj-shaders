/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Secondary variation of volumetric crepuscular god rays with warm gold highlights for Layer 4 main visual.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uRayDensity",
      "TYPE": "float",
      "DEFAULT": 14.0,
      "MIN": 3.0,
      "MAX": 24.0
    },
    {
      "NAME": "uAngle",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": -1.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHaze",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.2,
      "MAX": 1.8
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
const float PI = 3.14159265;

float noise2(vec2 p) {
    return fract(sin(dot(p, vec2(43.12, 11.58))) * 43758.5453);
}

float fbm2(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for(int i = 0; i < 4; i++) {
        f += w * noise2(p);
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 lightPos = vec2(uAngle * 1.2, 1.5);
    vec2 dir = uv - lightPos;
    float r = length(dir);
    float theta = atan(dir.y, dir.x);
    
    float rays = sin(theta * uRayDensity + tCircle.x * 2.0) * 0.5 + 0.5;
    rays += cos(theta * (uRayDensity * 0.7) - tCircle.y * 2.5) * 0.5;
    rays /= (1.0 + r * 1.2);
    
    vec2 hazeUV = uv * 1.5 - tCircle * 0.1;
    float smoke = fbm2(hazeUV * 2.5) * uHaze;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float intensity = (rays * 0.6 + smoke * 0.4) / (r + 0.3);
    intensity *= (1.0 + audioBoost * 1.8);
    
    vec3 col = vec3(0.0);
    col += mix(vec3(0.1, 0.05, 0.25), vec3(0.0, 0.6, 0.9), clamp(intensity * 0.4, 0.0, 1.0));
    col += vec3(1.0, 0.85, 0.5) * max(0.0, intensity - 1.0) * 0.9;
    col += vec3(0.2, 0.7, 0.5) * smoke * 0.4;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

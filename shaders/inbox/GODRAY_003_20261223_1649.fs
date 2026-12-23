/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Volumetric crepuscular god rays piercing through atmospheric haze for Layer 4 main visual loop.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uRayDensity",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 3.0,
      "MAX": 24.0
    },
    {
      "NAME": "uAngle",
      "TYPE": "float",
      "DEFAULT": -0.4,
      "MIN": -1.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHaze",
      "TYPE": "float",
      "DEFAULT": 0.8,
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

float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float fbm(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for(int i = 0; i < 4; i++) {
        f += w * noise(p);
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 lightPos = vec2(uAngle * 1.5, 1.2 + tCircle.x * 0.1);
    vec2 dir = uv - lightPos;
    float r = length(dir);
    float theta = atan(dir.y, dir.x);
    
    float rays = sin(theta * uRayDensity + tCircle.y * 2.0) * 0.5 + 0.5;
    rays += sin(theta * (uRayDensity * 0.5) - tCircle.x * 3.0) * 0.5;
    rays /= (1.0 + r * 1.5);
    
    vec2 hazeUV = uv * 2.0 + tCircle * 0.2;
    float smoke = fbm(hazeUV * 2.0) * uHaze;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float intensity = (rays * 0.7 + smoke * 0.3) / (r + 0.2);
    intensity *= (1.0 + audioBoost * 1.5);
    
    vec3 col = vec3(0.0);
    col += mix(vec3(0.05, 0.1, 0.3), vec3(0.0, 0.8, 1.0), clamp(intensity * 0.5, 0.0, 1.0));
    col += vec3(0.9, 0.95, 1.0) * max(0.0, intensity - 1.2) * 0.8;
    col += vec3(0.4, 0.2, 0.6) * smoke * 0.5;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

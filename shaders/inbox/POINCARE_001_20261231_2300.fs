/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Infinite hyperbolic tile iterations pack densely toward a golden-rimmed circular boundary.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.6
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uHueStep",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.3,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    
    vec2 p = uv;
    float iterCount = 0.0;
    
    for (int i = 0; i < 8; i++) {
        if (dot(p, p) > 0.95) break;
        float r2 = dot(p, p);
        p = p * (2.0 / (1.0 + r2)) - vec2(sin(t), cos(t)) * 0.2;
        iterCount += 1.0;
    }
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.5, 0.9) * (iterCount / 8.0) * uGlow;
    col += vec3(0.9, 0.7, 0.2) * smoothstep(0.9, 1.0, r);
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}

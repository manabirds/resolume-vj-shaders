/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "An infinite architectural tunnel of sacred geometry unfolds concentric kaleidoscopic polygon walls.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float mid = pow(clamp(audioMed + uAudioMid, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float segments = 6.0;
    float a = mod(theta, 6.2831853 / segments) - 3.14159265 / segments;
    vec2 p = r * vec2(cos(a), sin(a));
    
    float d = 0.0;
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float scale = uScale * (1.5 + fi * 0.8);
        vec2 q = fract(p * scale + vec2(t * 0.2, 0.0)) - 0.5;
        float shape = abs(q.x) + abs(q.y) - 0.3;
        float intensity = smoothstep(0.02, 0.0, abs(shape)) * (1.0 / (fi + 1.0));
        col += vec3(0.1 + fi * 0.2, 0.6, 1.0 - fi * 0.2) * intensity * (1.0 + mid);
    }
    
    col *= uGlow;
    gl_FragColor = vec4(col, 1.0);
}

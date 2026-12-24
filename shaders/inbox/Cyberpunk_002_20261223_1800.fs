/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Mainstage EDM festival perspective neon tunnel rushing toward camera.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.01,
      "MAX": 0.2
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
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    // Perspective tunnel coordinates
    vec2 p = uv * uScale;
    float r = length(p);
    float theta = atan(p.y, p.x);
    
    float z = 1.0 / (r + 0.1) + t * 2.0;
    float grid = abs(fract(z) - 0.5);
    
    vec3 col = vec3(0.0);
    float gate = smoothstep(0.4, 0.45, abs(sin(z * 3.14159)));
    col += vec3(0.0, 0.9, 1.0) * gate / (r + 0.1) * (1.0 + audioKick);
    col += vec3(1.0, 0.1, 0.6) * smoothstep(0.02, 0.0, abs(r - 0.8));
    
    gl_FragColor = vec4(col, 1.0);
}

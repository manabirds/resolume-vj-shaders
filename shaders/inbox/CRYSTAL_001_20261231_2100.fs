/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Sharp faceted crystal structures refract light into intense diamond sparkles across the full screen space.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uSparkle",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.3,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProg = mod(TIME * uSpeed * 0.1, 1.0);
    
    vec2 gv = fract(uv * uScale + loopProg) - 0.5;
    float d = length(gv);
    
    float sparkle = pow(max(1.0 - d * 2.0, 0.0), 4.0) * uSparkle;
    float flash = shapeAudio(uAudioHigh) * 2.0;
    
    vec3 col = vec3(0.2, 0.6, 1.0) * sparkle * (1.0 + flash);
    col += vec3(0.8, 0.9, 1.0) * smoothstep(0.05, 0.0, abs(gv.x * gv.y));
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}

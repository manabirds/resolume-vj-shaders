/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mirrored dual-axis galvanometer laser wings snap across crisp angular segments in pitch-black space, flaring with hot white pinpoint dwell blooms at every sharp vertex.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.8
    },
    {
      "NAME": "uDwell",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x); // Mirror X
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * TWO_PI;
    
    vec3 col = vec3(0.0);
    vec2 a = vec2(0.1 * uSpread, -0.3);
    vec2 b = vec2(0.4 * uSpread + 0.1 * sin(t), 0.2);
    vec2 c = vec2(0.2 * uSpread, 0.4);
    
    vec2 pa = uv - a, ba = b - a;
    float h1 = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    float d1 = length(pa - ba * h1);
    
    vec2 pb = uv - b, cb = c - b;
    float h2 = clamp(dot(pb, cb) / max(dot(cb, cb), 1e-5), 0.0, 1.0);
    float d2 = length(pb - cb * h2);
    
    float line = min(d1, d2);
    float lineMask = smoothstep(0.008 * uGlow, 0.0, line);
    
    float dwellPt = exp(-length(uv - b) * 30.0) * uDwell;
    
    col += vec3(0.0, 0.9, 1.0) * lineMask;
    col += vec3(1.0, 1.0, 1.0) * dwellPt;
    
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * 1.3;
    
    gl_FragColor = vec4(col, clamp(alpha, 0.0, 1.0));
}

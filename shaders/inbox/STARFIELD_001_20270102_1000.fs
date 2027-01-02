/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp radial comet trails accelerate outward from a clean pitch-black central safe circle into wide negative space, elongating distant pinpoints into blazing speed streaks passing rapidly past the viewer.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float phi = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  float sectors = 28.0 * uDensity;

  for (int l = 0; l < 4; l++) {
    float fl = float(l);
    float sec = floor((phi / TWO_PI + 0.5) * sectors + fl * 4.3);
    float h = hash21(vec2(sec, fl + 1.0));
    float h2 = hash21(vec2(fl, sec));

    float speedMult = 0.6 + 0.5 * h + kick * 0.8;
    float cycle = fract(t * 0.3 * speedMult + h);

    float cometDist = uSpread + cycle * (1.2 - uSpread);
    float angleCenter = (sec + 0.5) / sectors * TWO_PI - TWO_PI * 0.5;
    vec2 cometHead = vec2(cos(angleCenter), sin(angleCenter)) * cometDist;
    vec2 cometTail = vec2(cos(angleCenter), sin(angleCenter)) * max(uSpread, cometDist - uTrailLength * cycle);

    vec2 pa = uv - cometTail, ba = cometHead - cometTail;
    float k = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    float d = length(pa - ba * k);

    float headBright = exp(-length(uv - cometHead) * (20.0 - 8.0 * kick));
    float streak = (0.0015 / (d + 0.001)) * smoothstep(0.0, 1.0, k) * (0.8 + 0.6 * h2);

    vec3 cometColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.6, 0.2, 1.0), h);
    col += (cometColor * streak + vec3(1.0) * headBright * 1.5) * smoothstep(uSpread, uSpread + 0.08, cometDist);
  }

  col *= smoothstep(uSpread, uSpread + 0.1, r);
  col = col / (1.0 + col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}

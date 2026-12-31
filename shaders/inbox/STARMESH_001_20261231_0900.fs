/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking straight wireframe chords weave an intricate sacred star-polygon rosette surrounding a wide pitch-black center disk while counter-stepping illumination glides across symmetric facets.",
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
      "MAX": 2.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.012,
      "MIN": 0.002,
      "MAX": 0.04
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.35,
      "MAX": 0.7
    },
    {
      "NAME": "uVertices",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "uChordStep",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float n = floor(uVertices);
  float sector = 6.2831853 / n;
  float fa = mod(a + t * 0.2, sector) - sector * 0.5;
  
  vec2 p1 = r * vec2(cos(fa), sin(fa));
  float chordDist = abs(p1.x * sin(1.0) - p1.y * cos(1.0) - 0.4 * uScale);
  
  float lineVal = uGlow / max(chordDist, 0.001);
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  lineVal *= (1.0 + audioMod * 0.8);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * lineVal * smoothstep(uCenterGap, uCenterGap + 0.1, r);
  col = col / (1.0 + col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}

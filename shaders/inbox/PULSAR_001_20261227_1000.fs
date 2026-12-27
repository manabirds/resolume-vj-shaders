/*{
  "ISFVSN": "2.0",
  "TYPE": "FESTIVAL_SOURCE",
  "DESCRIPTION": "Twin collimated lighthouse beams whirl rapidly from a tilted incandescent star core, projecting crisp concentric shock shells across expansive surrounding pitch-black canvas space.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uRingFreq",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uBeamCount",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 1.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBeamTightness",
      "TYPE": "float",
      "DEFAULT": 40.0,
      "MIN": 10.0,
      "MAX": 120.0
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
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float kick = shapeAudio(uAudioLow);
  float rot = t * 1.5;
  
  float ringWave = sin(r * uRingFreq - t * 4.0);
  float rings = pow(max(ringWave, 0.0), 8.0) * (1.0 + kick * 2.0);
  
  float beamAngle = mod(theta - rot, 6.2831853);
  float beam = pow(abs(cos(beamAngle * uBeamCount * 0.5)), uBeamTightness);
  beam *= smoothstep(0.8, 0.0, r);
  
  float core = 0.03 / (r + 0.01) * (0.8 + 0.4 * sin(t * 8.0));
  core *= (1.0 + kick * 3.0);
  
  vec3 col = vec3(0.0);
  vec3 iceBlue = vec3(0.1, 0.7, 1.0);
  vec3 cyan = vec3(0.0, 0.9, 0.8);
  vec3 white = vec3(1.0);
  
  col += iceBlue * rings * 1.5;
  col += cyan * beam * 2.0;
  col += white * core;
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}

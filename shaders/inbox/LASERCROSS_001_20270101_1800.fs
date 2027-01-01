/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-intensity stage laser beams fire from opposite corners, intersecting at brilliant white nodes across a dark atmospheric void.",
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
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uSweepAmp",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uBeamWidth",
      "TYPE": "float",
      "DEFAULT": 0.008,
      "MIN": 0.002,
      "MAX": 0.03
    },
    {
      "NAME": "uEmitterSpread",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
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

  uv *= uScale;
  float beamDist = 1.0;

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angle = t * 0.5 + fi * 1.5707963;
    vec2 origin = vec2(cos(angle), sin(angle)) * uEmitterSpread;
    vec2 dir = normalize(vec2(-origin.y, origin.x));
    
    vec2 pa = uv - origin;
    float h = dot(pa, dir);
    vec2 perp = pa - dir * h;
    beamDist = min(beamDist, length(perp));
  }

  float beam = uBeamWidth / max(beamDist, 0.0001);
  beam = pow(beam, 1.5) * uGlow;

  vec3 col = vec3(0.0, 0.8, 1.0) * beam;
  col += vec3(0.9, 0.2, 0.9) * (beam * 0.5);
  col = col / (1.0 + col);
  col = max(col - 0.02, 0.0);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}

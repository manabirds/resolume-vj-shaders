/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A complex 3D parametric knot tube tumbles through open space, energized by glowing energy pulses racing along its interlocking loops.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uKnotP",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uKnotQ",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 9.0
    },
    {
      "NAME": "uTubeRadius",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.4,
      "MAX": 1.6
    },
    {
      "NAME": "uAudioMid",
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  float minDist = 10.0;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  const int STEPS = 30;
  for (int i = 0; i < STEPS; i++) {
    float phi = float(i) * 6.2831853 / float(STEPS);
    float rKnot = 0.5 + 0.1 * cos(uKnotQ * phi);
    float x = rKnot * cos(uKnotP * phi + t);
    float y = rKnot * sin(uKnotP * phi + t);
    float z = 0.2 * sin(uKnotQ * phi);
    
    // simple rotation
    float c = tCircle.x, s = tCircle.y;
    float xr = x * c - z * s;
    float zr = x * s + z * c;
    
    vec2 knotPos = vec2(xr, y) * uScale;
    float d = length(uv - knotPos);
    minDist = min(minDist, d);
  }
  
  float tube = smoothstep(uTubeRadius * (1.0 + audioBoost * 0.5), 0.0, minDist);
  vec3 col = vec3(0.1, 0.8, 1.0) * tube * (2.0 + audioBoost * 2.0);
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}

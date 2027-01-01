/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A continuous hyper-red and electric blue 3D torus knot twists through space like a glowing neon pipeline, reflecting ambient light along its polished metallic skin.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float minDist = 10.0;
  float depthZ = 0.0;
  float cA = cos(t), sA = sin(t);
  mat3 rot = mat3(cA, 0.0, sA, 0.0, 1.0, 0.0, -sA, 0.0, cA);
  for (int i = 0; i < 40; i++) {
    float ft = float(i) / 40.0 * 6.2831853;
    float r = 0.35 + 0.1 * cos(uKnotQ * ft);
    vec3 p3 = vec3(r * cos(uKnotP * ft), r * sin(uKnotP * ft), 0.15 * sin(uKnotQ * ft));
    p3 = rot * p3;
    p3 *= uScale;
    vec2 pt = p3.xy / (1.0 - p3.z * 0.5);
    float d = length(uv - pt);
    if (d < minDist) {
      minDist = d;
      depthZ = p3.z;
    }
  }
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 2.0;
  float tube = smoothstep(uTubeRadius, 0.0, minDist);
  vec3 col = vec3(0.9, 0.1, 0.3) * tube * (1.0 + audioBoost);
  col += vec3(0.1, 0.6, 1.0) * smoothstep(uTubeRadius * 2.0, uTubeRadius, minDist);
  col /= (1.0 + depthZ * 0.5);
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}

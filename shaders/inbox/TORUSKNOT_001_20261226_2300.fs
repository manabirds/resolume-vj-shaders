/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A 3D parametric torus knot neon tube twists gracefully through space while casting soft atmospheric glows.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  float minDist = 10.0;
  for (int i = 0; i < 40; i++) {
    float phi = float(i) * 0.157;
    float r = 0.5 + 0.1 * cos(uKnotQ * phi);
    float x = r * cos(uKnotP * phi) * uScale;
    float y = r * sin(uKnotP * phi) * uScale;
    float z = 0.2 * sin(uKnotQ * phi);
    float c = cos(t), s = sin(t);
    mat2 rot = mat2(c, -s, s, c);
    vec2 pos2d = vec2(x, y) * rot;
    float d = length(uv - pos2d);
    minDist = min(minDist, d);
  }
  float tube = smoothstep(uTubeRadius, 0.0, minDist);
  col = vec3(0.0, 0.9, 1.0) * tube * (1.0 + pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 2.0);
  col += vec3(0.6, 0.1, 1.0) * smoothstep(uTubeRadius * 2.5, 0.0, minDist);
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}

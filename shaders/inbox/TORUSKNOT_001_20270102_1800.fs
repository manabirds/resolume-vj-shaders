/*{ "ISFVSN": "2.0", "DESCRIPTION": "A 3D parametric torus knot neon tube twists through deep space with brilliant rim illumination against a black void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec3 col = vec3(0.0);
  float minDist = 10.0;
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  for(int i=0; i<40; i++) {
    float phi = float(i) * 0.157;
    float r0 = 0.3 * uScale + 0.05 * cos(uKnotQ * phi + t);
    vec3 p3 = vec3(r0 * cos(uKnotP * phi), r0 * sin(uKnotP * phi), 0.2 * sin(uKnotQ * phi));
    float cosT = cos(t * 0.5), sinT = sin(t * 0.5);
    mat3 rot = mat3(cosT, 0.0, sinT, 0.0, 1.0, 0.0, -sinT, 0.0, cosT);
    p3 = rot * p3;
    vec2 p2 = p3.xy / (1.0 + p3.z * 0.5);
    float d = length(uv - p2);
    minDist = min(minDist, d);
  }
  float glow = uTubeRadius / (minDist * minDist + 0.0005);
  col = vec3(0.0, 0.85, 1.0) * glow * (1.0 + audioMod * 2.0);
  col /= (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}

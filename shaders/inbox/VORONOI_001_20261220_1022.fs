/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Luminous Voronoi stained-glass cells and faceted shading.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 }, { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 }, { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 p = uv * uScale;
  vec2 g = floor(p);
  vec2 f = fract(p);
  float mDist = 1.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 point = 0.5 + 0.5 * sin(t + 6.28 * (g + neighbor));
      vec2 diff = neighbor + point - f;
      float dist = length(diff);
      mDist = min(mDist, dist);
    }
  }
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec3 col = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.0, 1.0), mDist) * (1.0 + mDist * uFacetDepth);
  col += vec3(0.2, 0.6, 1.0) * (1.0 - mDist) * uEdgeGlow * (1.0 + mid);
  gl_FragColor = vec4(col, 1.0);
}

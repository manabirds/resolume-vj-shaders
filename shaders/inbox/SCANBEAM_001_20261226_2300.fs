/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Razor-sharp sweeping laser scan beams and stretched volumetric light streaks slice dynamically across the darkness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  for (float i = 0.0; i < 16.0; i++) {
    if (i >= uBeamCount) break;
    float angle = i * 0.785 + t * 0.2;
    vec2 dir = vec2(cos(angle), sin(angle));
    float dist = abs(dot(uv, dir));
    float beam = pow(clamp(1.0 - dist / uSpread, 0.0, 1.0), uSharpness);
    col += vec3(0.0, 0.9, 1.0) * beam * (1.0 + uAudioLow * 1.5);
  }
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}

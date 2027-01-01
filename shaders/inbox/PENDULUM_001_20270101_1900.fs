/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An array of glowing pendulum orbs suspended from top anchor points swings with differing frequencies, creating mesmerizing wave patterns and crossing light trails.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 2.0;
  for (int i = 0; i < 20; i++) {
    if (float(i) >= uOrbCount) continue;
    float fi = float(i);
    float pivotX = (fi - uOrbCount * 0.5) * 0.06;
    vec2 pivot = vec2(pivotX, 0.5);
    float freq = 1.0 + fi * uDetune;
    float ang = 0.6 * sin(t * freq + fi * 0.15);
    vec2 orbPos = pivot + vec2(sin(ang), -cos(ang)) * 0.6;
    vec2 pa = uv - pivot, ba = orbPos - pivot;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    float dThread = length(pa - ba * h);
    float thread = smoothstep(0.003, 0.0, dThread);
    float dOrb = length(uv - orbPos);
    float orb = smoothstep(uOrbSize, 0.0, dOrb);
    col += vec3(0.2, 0.6, 1.0) * thread * 0.3;
    col += vec3(0.7, 0.3, 1.0) * orb * (1.0 + audioBoost);
    col += vec3(1.0, 1.0, 1.0) * smoothstep(uOrbSize * 0.5, 0.0, dOrb);
  }
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}

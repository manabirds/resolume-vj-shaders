/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Seamless dual-arc Truchet circuit pathways weave across a pitch-black void as luminous energy packets race smoothly through every curved junction.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int s = 0; s < 2; s++) {
    float sF = (s == 0) ? 1.0 : 2.0;
    float scale = uScale * sF;
    vec2 p = uv * scale;
    vec2 id = floor(p);
    vec2 gv = fract(p) - 0.5;

    float h = hash21(id + float(s) * 41.0);
    if (h > 0.5) gv.x = -gv.x;

    // Diagonal dual arcs
    vec2 p1 = gv - vec2(0.5, 0.5);
    vec2 p2 = gv - vec2(-0.5, -0.5);
    float d1 = abs(length(p1) - 0.5);
    float d2 = abs(length(p2) - 0.5);
    float d = min(d1, d2);

    float arcAng = (d1 < d2) ? atan(p1.y, p1.x) : atan(p2.y, p2.x);
    float packet = pow(0.5 + 0.5 * sin(arcAng * 4.0 - t * 6.0 + h * 6.2831853), 16.0);

    float wire = smoothstep(uLineWidth, uLineWidth * 0.2, d);
    float glow = exp(-d * 30.0);

    vec3 cCol = (s == 0) ? vec3(0.05, 0.8, 1.0) : vec3(1.0, 0.2, 0.8);
    float layerWeight = (s == 0) ? 1.0 : uMultiScale;
    col += (cCol * wire * 0.6 + vec3(1.0) * packet * wire * 2.0 + cCol * glow * 0.4) * layerWeight * (1.0 + kick * 0.7);
  }

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}

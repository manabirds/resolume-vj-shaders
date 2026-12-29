/*{
  "DESCRIPTION": "LASERFAN v3 - Sweeping stage laser fan arrays with volumetric haze scatter and multi-bank strobing",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LASERFAN", "Stage", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uBeams", "TYPE": "float", "DEFAULT": 11.0, "MIN": 5.0, "MAX": 19.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.35, 0.68)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  vec2 origins[3];
  origins[0] = vec2(-0.62, -0.52);
  origins[1] = vec2( 0.0,  -0.56);
  origins[2] = vec2( 0.62, -0.52);

  int beams = int(clamp(uBeams, 5.0, 19.0));
  for (int b = 0; b < 3; b++) {
    float fb = float(b);
    vec2 p = uv - origins[b];
    float r = length(p);
    float ang = atan(p.y, p.x) - 1.5707963;
    float sweep = 0.35 * sin(t * (1.1 + fb * 0.25) + fb * 2.1);

    float fan = 0.0;
    for (int i = 0; i < 19; i++) {
      if (i >= beams) break;
      float fi = float(i) / max(1.0, float(beams - 1)) - 0.5;
      float targetA = fi * 1.15 + sweep;
      float dA = abs(ang - targetA);
      fan += exp(-dA * (85.0 - 25.0 * min(1.0, r))) * exp(-r * 0.65);
    }

    float emitter = exp(-r * 16.0) * 1.1;
    col += pal(fb * 0.3 + t * 0.08 + r * 0.2) * (fan * 0.7 + emitter);
  }

  float haze = 0.14 * (0.5 + 0.5 * sin(uv.x * 5.0 + t * 0.8) * cos(uv.y * 4.0 - t * 0.6));
  col += pal(0.58 + uv.y * 0.3) * haze;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}

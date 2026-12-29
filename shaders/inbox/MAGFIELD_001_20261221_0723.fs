/*{
  "DESCRIPTION": "MAGFIELD v3 - Flowing magnetic dipole field lines between orbiting poles with glowing flux pulses",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MAGFIELD", "Field", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uLines", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.34, 0.68)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p1 = vec2(-0.42 + 0.1 * cos(t * 0.8), 0.14 * sin(t * 0.65));
  vec2 p2 = vec2( 0.42 - 0.1 * cos(t * 0.7), -0.14 * sin(t * 0.75));
  vec2 p3 = vec2( 0.05 * sin(t * 1.1), 0.34 * cos(t * 0.55));

  float ang1 = atan(uv.y - p1.y, uv.x - p1.x);
  float ang2 = atan(uv.y - p2.y, uv.x - p2.x);
  float ang3 = atan(uv.y - p3.y, uv.x - p3.x);
  float pot = ang1 - ang2 + 0.5 * ang3;

  float flux = sin(pot * uLines * 0.5 + t * 1.6);
  float line = exp(-abs(flux) * 9.5);
  float fine = exp(-abs(sin(pot * uLines - t * 2.1)) * 16.0) * 0.45;

  float d1 = length(uv - p1);
  float d2 = length(uv - p2);
  float d3 = length(uv - p3);
  float poles = exp(-d1 * 10.0) + exp(-d2 * 10.0) + exp(-d3 * 12.0) * 0.7;

  float wave = 0.65 + 0.35 * sin((d1 - d2) * 14.0 - t * 3.0);
  vec3 col = pal(0.55 + pot * 0.08 + t * 0.06) * (line + fine) * wave
           + pal(0.08 + t * 0.09) * poles * 1.1;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}

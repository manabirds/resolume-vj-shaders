/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "uBloom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float polySDF(vec2 p, float sides) {
  float a = atan(p.y, p.x) + 3.1415926;
  float r = 6.2831853 / sides;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audio = pow(clamp(max(uAudioBass, audioBass), 0.0, 1.0), 2.5);

  float r = length(uv);
  if(r < 0.005) { gl_FragColor = vec4(0.0, 0.0, 0.0, 1.0); return; }

  float z = 1.0 / r;
  float zWrap = mod(z + t * 0.8, 1.0);
  float ringIdx = floor(z + t * 0.8);

  vec2 p = uv * z;
  float rotA = ringIdx * 0.25 + t * 0.1;
  mat2 rot = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));
  p = rot * p;

  float sides = floor(uSides);
  float poly = polySDF(p, sides);
  float gateDist = abs(poly - 2.5);
  float gate = 0.06 / (gateDist + 0.04);

  float ringPulse = smoothstep(0.4, 0.0, abs(zWrap - 0.5));
  gate *= (1.0 + ringPulse * (1.2 + audio * 2.5));

  vec3 colCyan = vec3(0.0, 0.95, 1.0);
  vec3 colMag = vec3(1.0, 0.05, 0.65);
  vec3 gateCol = mix(colCyan, colMag, 0.5 + 0.5 * sin(ringIdx * 0.6 + hueShift * 6.28318));

  vec3 col = gateCol * gate * uBloom * (0.8 + 0.4 * r);
  col += vec3(0.9, 0.95, 1.0) * pow(clamp(gate * 0.18, 0.0, 1.0), 3.0);
  col *= smoothstep(0.0, 0.15, r);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

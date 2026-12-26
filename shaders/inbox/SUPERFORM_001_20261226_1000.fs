/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Nested luminous contours trace a symmetrical Gielis superformula emblem that morphs smoothly between ornate floral polygons and sharp geometric stars in open black space. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uLobes",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uMorph",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 3.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float m = uLobes;
  float a = 1.0, b = 1.0;
  float n1 = 0.3, n2 = 1.7, n3 = 1.7 + sin(t) * uMorph;
  
  float part1 = pow(abs(cos(m * theta * 0.25) / a), n2);
  float part2 = pow(abs(sin(m * theta * 0.25) / b), n3);
  float rad = pow(part1 + part2, -1.0 / n1);
  
  float d = abs(r - rad * 0.45);
  float line = 1.0 - smoothstep(0.0, 0.015 + 0.01 * sin(t * 2.0), d);
  
  vec3 col = vec3(0.1, 0.8, 1.0) * line * uGlow;
  col += vec3(0.8, 0.2, 0.9) * line * 0.5;
  col = acesApprox(col);
  
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, lum);
  
  gl_FragColor = vec4(col * alpha, alpha);
}

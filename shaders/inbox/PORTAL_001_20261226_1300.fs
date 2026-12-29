/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested octagonal neon wireframe frames recede into an infinite pitch-black abyss while rotating slowly in alternating directions.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSides",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": -1.5,
      "MAX": 1.5
    },
    {
      "NAME": "uFrameWidth",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
float polySdf(vec2 p, float n) {
  float a = atan(p.y, p.x);
  float r = length(p);
  float b = 6.2831853 / n;
  return cos(floor(0.5 + a / b) * b - a) * r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioFlash = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float scale = exp(-fract(fi / 10.0 - t * 0.2) * 3.0);
    
    float ang = fi * uTwist + t;
    mat2 rot = mat2(cos(ang), sin(ang), -sin(ang), cos(ang));
    vec2 p = rot * uv / scale;
    
    float d = abs(polySdf(p, uSides) - 0.5);
    float frame = smoothstep(uFrameWidth, 0.0, d);
    
    vec3 pal = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.1, 0.5, 0.9) + fi * 0.1));
    col += frame * pal * scale * (1.0 + audioFlash);
  }

  col = (1.0 - exp(-col * 1.3));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;

  gl_FragColor = vec4(col, alpha);
}

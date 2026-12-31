/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A shifting lattice of analytical polygonal crystal facets bends ambient light into sharp chromatic dispersion rays and brilliant specular caustic flashes.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uRoughness",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 p = uv * uScale + tCircle * 0.3;
  vec2 n = floor(p), f = fract(p);
  float d1 = 8.0, d2 = 8.0;
  vec2 mCell = vec2(0.0);
  
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < d1) {
        d2 = d1;
        d1 = d;
        mCell = g + o;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }
  
  float edge = d2 - d1;
  float facetVal = smoothstep(0.0, 0.4, edge);
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float dispDist = uDispersion * (1.0 + audioBoost * 0.8);
  
  vec3 col = vec3(0.0);
  col.r += pow(max(0.0, 1.0 - abs(edge - 0.15 * dispDist)), 4.0);
  col.g += pow(max(0.0, 1.0 - abs(edge - 0.10)), 4.0);
  col.b += pow(max(0.0, 1.0 - abs(edge - 0.05 / dispDist)), 4.0);
  
  vec3 gemCol = palette(length(mCell) * 0.2 + uHueShift, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col *= gemCol * (2.0 + audioBoost * 1.5);
  
  float specular = pow(max(0.0, 1.0 - sqrt(d1)), 8.0) * (1.0 + uRoughness);
  col += vec3(specular) * (0.8 + audioBoost * 1.2);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}

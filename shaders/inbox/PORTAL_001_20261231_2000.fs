/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An infinite-mirror polygonal neon corridor recedes into a pitch-black abyss while framing a spacious central void designed for live overlay.",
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
float sdPolygon(vec2 p, float n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float b = 6.2831853 / n;
  float d = cos(floor(0.5 + a / b) * b - a) * length(p);
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float z = fract(fi / 10.0 - t * 0.15 + audioBoost * 0.1);
    float scale = exp(-z * 2.5);
    
    float ang = fi * uTwist + t * 0.2;
    float cs = cos(ang), sn = sin(ang);
    mat2 rot = mat2(cs, -sn, sn, cs);
    
    vec2 p = rot * (uv * scale);
    float d = abs(sdPolygon(p, uSides) - 0.4);
    
    float glow = smoothstep(uFrameWidth, 0.0, d) * z;
    vec3 layerCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.6, 0.1, 0.9), fi / 10.0);
    col += layerCol * glow * 2.5;
  }
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}

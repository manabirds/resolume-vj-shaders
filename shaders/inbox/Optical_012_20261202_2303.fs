/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "rotSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  // Rotate coordinates
  float ang1 = t * rotSpeed;
  float ang2 = -t * rotSpeed * 0.7;
  
  mat2 rot1 = mat2(cos(ang1), -sin(ang1), sin(ang1), cos(ang1));
  mat2 rot2 = mat2(cos(ang2), -sin(ang2), sin(ang2), cos(ang2));
  
  vec2 uv1 = rot1 * uv * scale;
  vec2 uv2 = rot2 * uv * scale;
  
  // Interference pattern
  float p1 = sin(uv1.x * complexity + sin(uv1.y * 0.5 + t));
  float p2 = cos(uv2.y * complexity - cos(uv2.x * 0.5 - t));
  
  float pattern = abs(p1 + p2);
  pattern = smoothstep(0.1, 0.9, pattern);
  
  // Color mapping
  float hue = fract(hueShift + length(uv) * 0.2 + t * 0.05 + pattern * 0.3);
  vec3 col = hsv2rgb(vec3(hue, 0.8, pattern * glowIntensity));
  
  // Dark background control
  col += vec3(0.02, 0.03, 0.05);
  
  gl_FragColor = vec4(col, 1.0);
}
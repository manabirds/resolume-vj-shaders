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
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 20.0,
      "MIN": 5.0,
      "MAX": 50.0
    },
    {
      "NAME": "rotationSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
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
  vec4 K = vec4(1.0, 2.3333, 0.6666, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  // Rotate coordinate system
  float ang = t * rotationSpeed;
  float s = sin(ang), c = cos(ang);
  mat2 rot = mat2(c, -s, s, c);
  vec2 p1 = rot * uv;
  vec2 p2 = transpose(rot) * uv;
  
  // Pendulum wave offset
  vec2 offset1 = vec2(sin(t * 0.7) * 0.2, cos(t * 0.5) * 0.2);
  vec2 offset2 = vec2(cos(t * 0.6) * 0.2, sin(t * 0.8) * 0.2);
  
  // Moiré interference patterns
  float d1 = length(p1 + offset1);
  float d2 = length(p2 + offset2);
  
  float pattern1 = sin(d1 * density - t * 2.0);
  float pattern2 = cos(d2 * density + t * 1.5);
  
  float interference = abs(pattern1 - pattern2);
  float concentric = sin(atan(uv.y, uv.x) * 6.0 + t) * 0.5 + 0.5;
  
  float finalPattern = pow(1.0 - interference, 3.0) * concentric;
  
  // Luminous aesthetics & coloring
  float hue = fract(hueShift + length(uv) * 0.5 - t * 0.1);
  vec3 col = hsv2rgb(vec3(hue, 0.8, finalPattern * glowIntensity));
  
  // Vignette and dark background enforcement
  float vig = 1.0 - dot(uv, uv);
  col *= smoothstep(0.0, 1.0, vig);
  
  gl_FragColor = vec4(col, 1.0);
}
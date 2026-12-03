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
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 3.0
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
  uv *= zoom;
  
  float t = TIME * speed * 0.2;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float segments = floor(complexity);
  float sector = 3.14159265 * 2.0 / segments;
  a = mod(a, sector) - sector * 0.5;
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float d = 0.0;
  vec3 col = vec3(0.0);
  
  for(int i = 1; i <= 4; i++) {
    float fi = float(i);
    float phase = t + fi * 0.5;
    vec2 q = p * (1.0 + 0.2 * sin(phase));
    float pattern = abs(sin(q.x * 10.0 + phase) * cos(q.y * 10.0 - phase));
    float ring = abs(sin(r * (5.0 + fi) - t * 2.0));
    float stroke = smoothstep(0.05, 0.0, abs(pattern - ring));
    
    vec3 channelColor = hsv2rgb(vec3(hueShift + fi * 0.15 + r * 0.2 - t * 0.1, 0.8, 1.0));
    col += stroke * channelColor;
  }
  
  col *= glowIntensity;
  col = clamp(col, 0.0, 1.0);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}
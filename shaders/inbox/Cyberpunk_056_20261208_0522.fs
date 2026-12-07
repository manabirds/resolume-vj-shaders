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
      "NAME": "scaleSize",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, vec2 r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r.x, k.z * r.x), r.y);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scaleSize;
  
  float t = TIME * speed + audioBass * 0.5;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  
  vec3 col = vec3(0.0);
  float accum = 0.0;
  
  for(int i = 0; i < 5; i++) {
    float fi = float(i);
    float z = fract(t * 0.2 + fi / 5.0);
    float fade = smoothstep(0.0, 0.2, z) * smoothstep(1.0, 0.8, z);
    
    vec2 p = uv;
    float d = sdHexagon(p, vec2(0.3 + z * 1.5 + beat * 0.1));
    
    float intensity = 0.01 / (abs(d) + 0.01);
    vec3 baseCol = primaryColor.rgb;
    baseCol = hsv2rgb(rgb2hsv(baseCol) + vec3(hueShift + fi * 0.1, 0.0, 0.0));
    
    col += baseCol * intensity * fade * glow;
  }
  
  col += vec3(0.05, 0.1, 0.2) * (audioVolume * 0.5);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
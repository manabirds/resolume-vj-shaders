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
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "roughness",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.05,
      "MAX": 1.0
    },
    {
      "NAME": "iridescence",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.8, 0.9, 1.0, 1.0]
    }
  ]
}*/
mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float noise(vec2 p) {
  return sin(p.x * 2.0) * cos(p.y * 2.0) + sin(p.x * 0.8 + p.y * 0.8);
}

float fbm(vec2 p, float t) {
  float f = 0.0;
  float amp = 0.5;
  for(int i = 0; i < 4; i++) {
    p += vec2(sin(t*0.5), cos(t*0.3));
    p *= rot(0.7);
    f += amp * noise(p);
    p *= 2.0;
    amp *= 0.5;
  }
  return f;
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  
  vec2 tc = uv * scale;
  vec2 tCircle = vec2(sin(t), cos(t)) * 0.5;
  
  float h1 = fbm(tc + tCircle, t);
  float h2 = fbm(tc - tCircle, -t);
  
  float height = (h1 + h2) * 0.5 + audioBass * 0.3 * beat;
  
  float eps = 0.01;
  float hR = fbm(tc + vec2(eps, 0.0) + tCircle, t);
  float hU = fbm(tc + vec2(0.0, eps) + tCircle, t);
  vec3 normal = normalize(vec3(h1 - hR, h1 - hU, roughness));
  
  vec3 lightDir = normalize(vec3(sin(t * 1.5), cos(t * 1.2), 0.8));
  float diff = max(dot(normal, lightDir), 0.0);
  
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);
  float spec = pow(max(dot(normal, halfDir), 0.0), 32.0);
  
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
  
  float irideVal = height * 2.0 + hueShift * 6.28318 + t;
  vec3 irideCol = palette(irideVal, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  
  vec3 baseCol = primaryColor.rgb * diff;
  vec3 col = baseCol + irideCol * iridescence * fresnel + vec3(1.0) * spec * (1.0 + audioMed * 1.5);
  
  col *= smoothstep(1.2, 0.4, length(uv));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Futuristic liquid mercury slime ripples across the display, reflecting distorted environment maps with hyper-glossy Fresnel rim highlights.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uGloss",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioMed",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float heightMap(vec2 p, float t) {
  return sin(p.x * 2.0 + t) * cos(p.y * 2.0 - t) + 0.5 * sin(p.x * 4.0 - t * 2.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  vec2 p = uv * uScale;
  float eps = 0.01;
  float h = heightMap(p, t);
  float hx = heightMap(p + vec2(eps, 0.0), t);
  float hy = heightMap(p + vec2(0.0, eps), t);
  
  vec3 normal = normalize(vec3(h - hx, h - hy, eps));
  vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
  
  float diff = max(dot(normal, lightDir), 0.0);
  float fresnel = pow(1.0 - max(dot(normal, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);
  
  vec3 col = vec3(0.8, 0.85, 0.9) * diff * uGloss;
  col += vec3(0.1, 0.7, 1.0) * fresnel;
  col += vec3(0.9, 0.2, 0.8) * pow(fresnel, 2.0);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}

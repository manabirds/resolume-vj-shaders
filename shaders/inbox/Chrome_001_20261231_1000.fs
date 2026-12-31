/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Molten liquid mercury pools and stretches seamlessly edge to edge, reflecting distorted neon studio highlights and razor-bright iridescent Fresnel rims across glossy undulating chrome swells.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 4.0
    },
    {
      "NAME": "uRoughness",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioLow",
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

float noise(vec2 p) {
  return sin(p.x * 2.0) * cos(p.y * 2.0);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  p *= uScale;
  float audioBass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 q = p + vec2(sin(t * 0.5), cos(t * 0.3)) * 0.5;
  float h = noise(q + vec2(t * 0.2)) + 0.5 * noise(q * 2.0 - vec2(t * 0.3));
  h += audioBass * 0.3;
  
  vec2 eps = vec2(0.01, 0.0);
  float hx = (noise(q + eps.xy + vec2(t * 0.2)) + 0.5 * noise((q + eps.xy) * 2.0)) - h;
  float hy = (noise(q + eps.yx + vec2(t * 0.2)) + 0.5 * noise((q + eps.yx) * 2.0)) - h;
  vec3 normal = normalize(vec3(-hx * 5.0, -hy * 5.0, 1.0));
  
  vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.5));
  float diff = max(dot(normal, lightDir), 0.0);
  float fresnel = pow(1.0 - max(dot(normal, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);
  
  vec3 irid = 0.5 + 0.5 * cos(6.2831853 * (normal.z * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.33, 0.67)));
  
  vec3 col = mix(vec3(0.1, 0.12, 0.15), vec3(0.8, 0.85, 0.9), diff);
  col += irid * fresnel * 1.5;
  col += vec3(1.0) * pow(diff, 16.0);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}

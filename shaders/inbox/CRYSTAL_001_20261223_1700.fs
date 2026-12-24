/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Full-frame faceted crystal refraction and prismatic diamond sparkles.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uSparkle",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.3,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

vec3 hash33(vec3 p) {
    p = fract(p * vec3(443.897, 441.423, 437.195));
    p += dot(p, p.yxz + 19.19);
    return fract(vec3((p.x + p.y) * p.z, (p.x + p.z) * p.y, (p.y + p.z) * p.x));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioH = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioHigh;
    
    vec2 p = uv * uScale;
    vec3 coord = vec3(p, t);
    vec3 h = hash33(floor(coord));
    
    vec3 normal = normalize(h * 2.0 - 1.0);
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
    
    float ndotl = max(dot(normal, lightDir), 0.0);
    float sparkle = pow(ndotl, 8.0) * uSparkle * (1.0 + audioH * 3.0);
    
    vec3 col = vec3(0.05, 0.15, 0.3) * (0.5 + 0.5 * normal.z);
    col += vec3(0.8, 0.95, 1.0) * sparkle;
    col += vec3(0.1, 0.7, 0.9) * pow(1.0 - abs(dot(uv, normalize(normal.xy))), 3.0);
    
    gl_FragColor = vec4(col, 1.0);
}

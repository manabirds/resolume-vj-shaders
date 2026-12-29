/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Sharp multi-faceted crystal structures refract ambient light into brilliant chromatic dispersion rays and sparkling diamond glints.",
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
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  mat2 rot = mat2(cos(t * 0.2), -sin(t * 0.2), sin(t * 0.2), cos(t * 0.2));
  vec2 p = rot * uv * uScale;
  
  vec2 ip = floor(p);
  vec2 fp = fract(p) - 0.5;
  
  float h = hash(ip);
  float facetAngle = h * 6.2831853 + t;
  vec2 normal = vec2(cos(facetAngle), sin(facetAngle));
  
  float ndot = dot(fp, normal);
  float edge = abs(ndot);
  
  float audioVal = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float sparkle = pow(clamp(1.0 - edge * 2.0, 0.0, 1.0), 4.0) * uSparkle * (1.0 + audioVal * 3.0);
  
  vec3 col = vec3(0.0);
  col.r += smoothstep(0.05, 0.0, abs(ndot - uDispersion));
  col.g += smoothstep(0.05, 0.0, abs(ndot));
  col.b += smoothstep(0.05, 0.0, abs(ndot + uDispersion));
  
  col *= (0.5 + 0.5 * sin(h * 10.0 + vec3(0.0, 2.0, 4.0)));
  col += vec3(1.0) * sparkle;
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}

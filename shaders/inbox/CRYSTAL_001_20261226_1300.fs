/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Sharp multi-faceted crystal shards refract background illumination into brilliant RGB chromatic dispersion beams across the entire plane.",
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
#define PI 3.14159265359

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec2 p = uv * uScale;
    p.x += sin(t * 0.5);
    p.y += cos(t * 0.5);
    
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    
    float h = hash21(id);
    float dist = length(f);
    
    float sparkle = pow(max(1.0 - dist * 2.0, 0.0), 4.0) * uSparkle;
    sparkle *= (1.0 + 3.0 * pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));
    
    vec3 col = vec3(0.0);
    col.r = sin(h * 6.28 + t + uDispersion) * sparkle;
    col.g = sin(h * 6.28 + t) * sparkle;
    col.b = sin(h * 6.28 + t - uDispersion) * sparkle;
    
    col += vec3(0.2, 0.6, 1.0) * (1.0 - smoothstep(0.0, 0.5, dist));
    
    gl_FragColor = vec4(col, 1.0);
}

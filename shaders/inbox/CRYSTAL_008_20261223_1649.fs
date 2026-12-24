/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Faceted crystal refraction and prismatic diamond sparkles for main visual loops.",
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
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv * uScale;
    float ang = t * 0.2;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    p = rot * p;
    
    vec2 gv = fract(p) - 0.5;
    vec2 id = floor(p);
    
    float n = sin(id.x * 12.9898 + id.y * 78.233) * 43758.5453;
    float angle = fract(n) * 6.28318 + t;
    
    vec2 facetDir = vec2(cos(angle), sin(angle));
    float d = dot(gv, facetDir);
    
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float spec = pow(clamp(1.0 - abs(d) * 2.0, 0.0, 1.0), 4.0) * uSparkle * (1.0 + audioBoost * 2.0);
    
    vec3 col = vec3(0.0);
    col.r += sin(d * 10.0 + t + uDispersion * 20.0) * 0.5 + 0.5;
    col.g += sin(d * 10.0 + t) * 0.5 + 0.5;
    col.b += sin(d * 10.0 + t - uDispersion * 20.0) * 0.5 + 0.5;
    
    col *= spec;
    col += vec3(0.05, 0.1, 0.2) * (1.0 - length(uv));
    
    gl_FragColor = vec4(col, 1.0);
}

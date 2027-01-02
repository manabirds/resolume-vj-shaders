/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["CRYSTAL"],
  "DESCRIPTION": "Sharp faceted crystal structures refract environmental light into brilliant diamond sparkles across the full frame.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float audioBoost = shapeAudio(uAudioHigh);
    
    vec2 p = uv * uScale;
    p = mat2(cos(t), -sin(t), sin(t), cos(t)) * p;
    
    vec2 g = fract(p) - 0.5;
    float d = length(g);
    float facet = sin(g.x * 6.283 + t) * cos(g.y * 6.283 - t);
    
    vec3 col = vec3(0.0);
    col.r += pow(abs(facet), 3.0) * uSparkle * (1.0 + 2.0 * audioBoost);
    col.g += pow(abs(sin(facet + uDispersion)), 3.0) * uSparkle;
    col.b += pow(abs(cos(facet - uDispersion)), 3.0) * uSparkle;
    
    col += vec3(0.1, 0.4, 0.8) * (1.0 - smoothstep(0.0, 0.5, d));
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}

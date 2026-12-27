/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "An interior kaleidoscopic gem chamber folds endlessly across mirrored octahedral planes, flashing sharp refracted shards and starburst diamond glints from edge to edge.",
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
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * TWO_PI;
    
    vec2 p = uv * uScale;
    p = abs(p) - 0.5;
    float ang = t * 0.2;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    p = rot * p;
    
    float pattern = sin(p.x * 3.0 + t) * cos(p.y * 3.0 - t);
    float facet = abs(pattern);
    
    float audioBoost = shapeAudio(uAudioHigh);
    float sparkle = pow(max(1.0 - facet, 0.0), 4.0) * uSparkle * (1.0 + 2.0 * audioBoost);
    
    vec3 col = vec3(0.0);
    col.r += smoothstep(0.1, 0.0, abs(facet - 0.2)) * (1.0 + uDispersion);
    col.g += smoothstep(0.1, 0.0, abs(facet - 0.3));
    col.b += smoothstep(0.1, 0.0, abs(facet - 0.4)) * (1.0 - uDispersion);
    col += vec3(1.0, 1.0, 1.0) * sparkle;
    
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}

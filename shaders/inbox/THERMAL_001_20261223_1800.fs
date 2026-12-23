/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Dynamic thermography heat-map and isotherm contours.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.4,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uContourBoost",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uHeatBias",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": -0.4,
      "MAX": 0.4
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
float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    float n00 = fract(sin(dot(i, vec2(12.9898, 78.233))) * 43758.5453);
    float n10 = fract(sin(dot(i + vec2(1.0, 0.0), vec2(12.9898, 78.233))) * 43758.5453);
    float n01 = fract(sin(dot(i + vec2(0.0, 1.0), vec2(12.9898, 78.233))) * 43758.5453);
    float n11 = fract(sin(dot(i + vec2(1.0, 1.0), vec2(12.9898, 78.233))) * 43758.5453);
    return mix(mix(n00, n10, u.x), mix(n01, n11, u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 rot = mat2(cos(0.8), sin(0.8), -sin(0.8), cos(0.8));
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p = rot * p * 2.0;
        a *= 0.5;
    }
    return v;
}

vec3 thermalColor(float t) {
    vec3 col;
    if (t < 0.25) {
        col = mix(vec3(0.0, 0.0, 0.5), vec3(0.0, 0.5, 1.0), t * 4.0);
    } else if (t < 0.5) {
        col = mix(vec3(0.0, 0.5, 1.0), vec3(0.5, 0.0, 0.8), (t - 0.25) * 4.0);
    } else if (t < 0.75) {
        col = mix(vec3(0.5, 0.0, 0.8), vec3(1.0, 0.3, 0.0), (t - 0.5) * 4.0);
    } else {
        col = mix(vec3(1.0, 0.3, 0.0), vec3(1.0, 1.0, 0.8), (t - 0.75) * 4.0);
    }
    return col;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale + tCircle * 0.3;
    float T = fbm(p) + uHeatBias;
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    T += audioBoost * 0.3 * sin(uv.x * 10.0 + t);
    T = clamp(T, 0.0, 1.0);
    
    vec3 col = thermalColor(T);
    
    // Isotherm contours
    float contour = abs(sin(T * 30.0));
    contour = pow(contour, 2.0) * uContourBoost;
    col += vec3(contour);
    
    gl_FragColor = vec4(col, 1.0);
}

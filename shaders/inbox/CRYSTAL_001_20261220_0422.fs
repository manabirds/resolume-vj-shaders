/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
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
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
const float PI = 3.14159265359;

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float hash(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    uv *= rot(t * 0.15);
    
    vec2 p = uv * uScale;
    vec2 g = fract(p) - 0.5;
    vec2 id = floor(p);
    
    float h = hash(id);
    float angle = h * 2.0 * PI + t;
    g *= rot(angle);
    
    float d = length(g);
    vec2 normal = normalize(g + 0.001);
    
    vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.2));
    vec3 n3 = normalize(vec3(normal, 0.5));
    float diff = max(dot(n3, lightDir), 0.0);
    
    float audioBoost = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
    float sparkle = pow(diff, 8.0) * uSparkle * (1.0 + 3.0 * audioBoost);
    
    vec3 colR = hsv2rgb(vec3(fract(h + hueShift - uDispersion), 0.8, sparkle));
    vec3 colG = hsv2rgb(vec3(fract(h + hueShift), 0.8, sparkle));
    vec3 colB = hsv2rgb(vec3(fract(h + hueShift + uDispersion), 0.8, sparkle));
    
    vec3 finalCol = vec3(colR.r, colG.g, colB.b);
    
    float baseGlow = smoothstep(0.6, 0.0, d) * 0.3;
    finalCol += vec3(0.05, 0.2, 0.4) * baseGlow;
    
    gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}

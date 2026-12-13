/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Abstract"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "twistAmount",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": -3.0,
      "MAX": 3.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.1, 0.8, 1.0, 1.0]
    }
  ]
}*/
vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.3, 0.20, 0.2 + hueShift);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float angle = theta + twistAmount * sin(r * scale - tCircle.x * 2.0);
    vec2 p = vec2(cos(angle), sin(angle)) * r;
    
    vec2 q = p;
    vec3 finalColor = vec3(0.0);
    
    for (float i = 0.0; i < 3.0; i++) {
        q = fract(q * density + tCircle * 0.2) - 0.5;
        float d_val = length(q) * exp(-length(p));
        vec3 col = palette(length(p) + i * 0.3 + tCircle.y * 0.1);
        d_val = sin(d_val * 8.0 + t * 2.0) / 8.0;
        d_val = abs(d_val);
        d_val = pow(0.01 / d_val, 1.2);
        finalColor += col * d_val;
    }
    
    float audioBoost = 1.0 + audioBass * 0.5;
    finalColor *= primaryColor.rgb * glowIntensity * audioBoost;
    finalColor = clamp(finalColor, 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, 1.0);
}

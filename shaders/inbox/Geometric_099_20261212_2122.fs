/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "rotationSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.1, 0.8, 1.0, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.2, 8.0) * (6.2831853 / 8.0);
    float beat = 0.5 + 0.5 * cos(phase * 6.2831853);
    float audioBoost = 1.0 + audioBass * 0.5;

    float r = length(uv);
    float a = atan(uv.y, uv.x) + t * rotationSpeed;

    float segments = density;
    float sector = 6.2831853 / segments;
    a = mod(a, sector) - sector * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r;

    float tunnel = 0.05 / abs(mod(r - t * 0.5, 0.2) - 0.1);
    float pattern = sin(p.x * 20.0 + t) * cos(p.y * 20.0 - t);
    
    float mandala = smoothstep(0.4, 0.1, abs(r - 0.3 * audioBoost)) * 2.0;
    mandala += smoothstep(0.2, 0.05, abs(r - 0.15)) * 1.5;

    float val = (tunnel * 0.5 + abs(pattern) * mandala) * glow;

    float baseHue = hueShift + r * 0.5 - t * 0.1;
    vec3 col = hsv2rgb(vec3(baseHue, 0.8, val)) * primaryColor.rgb;
    col += vec3(0.05, 0.1, 0.2) * (1.0 - r);

    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

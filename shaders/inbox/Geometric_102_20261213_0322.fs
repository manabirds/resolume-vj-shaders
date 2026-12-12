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
      "NAME": "segments",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.33,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "accentColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.6, 1.0]
    }
  ]
}*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    uv *= zoom;
    uv *= rot(t * 0.2);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float segAngle = 6.2831853 / segments;
    a = mod(a, segAngle) - segAngle * 0.5;
    
    uv = vec2(cos(a), sin(a)) * r;
    
    float pattern = sin(uv.x * 10.0 + t * 2.0) * cos(uv.y * 10.0 - t * 2.0);
    float mandala = abs(sin(r * 12.0 - t * 4.0 + (audioBass * 2.0))) / (abs(uv.x - uv.y) + 0.1);
    
    mandala += abs(cos(r * 6.0 + t)) * 0.5;
    
    float lineMask = smoothstep(0.05, 0.0, abs(fract(r * 3.0 - t * 0.5) - 0.5));
    
    vec3 colBase = hsv2rgb(vec3(r * 0.2 + hueShift + t * 0.05, 0.8, 1.0));
    vec3 col = colBase * mandala * 0.5 + accentColor.rgb * lineMask * 2.0;
    
    col *= smoothstep(2.5, 0.2, r);
    col *= glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}

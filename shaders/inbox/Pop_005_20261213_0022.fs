/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "elementChoice",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.2, 0.6, 1.0]
    }
  ]
}*/
float sdHeart(vec2 p) {
    p.y -= 0.1;
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35;
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * ((p.x - p.y > 0.0) ? -1.0 : 1.0);
}

float sdStar(vec2 p, float r, int n, float m) {
    float an = 3.14159265 / float(n);
    float en = 3.14159265 / m;
    vec2 acs = vec2(cos(an), sin(an));
    vec2 ecs = vec2(cos(en), sin(en));
    float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
    p = length(p) * vec2(cos(bn), abs(sin(bn)));
    p -= r * acs;
    p += ecs * clamp(-dot(p, ecs), 0.0, r * acs.y / ecs.y);
    return length(p) * sign(p.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    uv *= scale;
    float pulse = 1.0 + 0.15 * sin(t * 2.0) + audioBass * 0.2;
    uv /= pulse;
    
    vec2 p = uv;
    float dHeart = sdHeart(p * 1.2);
    float dStar = sdStar(p, 0.6, 5, 2.5);
    
    float d = mix(dHeart, dStar, step(0.5, elementChoice));
    
    vec3 col = vec3(0.0);
    if (d < 0.0) {
        float rim = smoothstep(0.0, -0.1, d);
        vec3 base = primaryColor.rgb;
        base = hsv2rgb(mod(rgb2hsv(base) + vec3(hueShift + t * 0.1, 0.0, 0.0), 1.0));
        col = base * (0.8 + 0.5 * rim) + vec3(0.2 * sin(p.x * 10.0 + t));
        col += vec3(0.3 * smoothstep(0.0, -0.05, d + 0.05));
    }
    
    float sparkle = pow(max(0.0, 1.0 - length(p * 3.0)), 4.0) * (0.5 + 0.5 * sin(t * 4.0));
    col += sparkle * vec3(1.0, 0.9, 0.6) * glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

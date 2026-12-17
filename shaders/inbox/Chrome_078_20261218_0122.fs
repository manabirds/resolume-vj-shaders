/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Chrome"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "roughness",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "metalness",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    }
  ],
  "CREDIT": "Resolume Arena Expert"
}*/
// Simple hash/noise for 2D domain warping
float hash(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash(i);
    float b = hash(i + vec2(1.0, 0.0));
    float c = hash(i + vec2(0.0, 1.0));
    float d = hash(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec2 tOffset = vec2(cos(t), sin(t)) * 0.5;
    
    // Domain Warp
    vec2 q = vec2(fbm(p * scale + tOffset), fbm(p * scale + vec2(5.2, 1.3) - tOffset));
    vec2 r = vec2(fbm(p * scale + q + vec2(1.7, 9.2)), fbm(p * scale + q + vec2(8.3, 2.8)));
    float f = fbm(p * scale + r);
    
    // Compute analytical normals for 2.5D surface
    float eps = 0.01;
    float fx = fbm(p * scale + r + vec2(eps, 0.0)) - fbm(p * scale + r - vec2(eps, 0.0));
    float fy = fbm(p * scale + r + vec2(0.0, eps)) - fbm(p * scale + r - vec2(0.0, eps));
    vec3 normal = normalize(vec3(-fx * 5.0, -fy * 5.0, 1.0));
    
    // Lighting & Reflection approximation
    vec3 lightDir = normalize(vec3(cos(t * 2.0), sin(t * 2.0), 1.0));
    float ndotl = max(dot(normal, lightDir), 0.0);
    
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfDir = normalize(lightDir + viewDir);
    float spec = pow(max(dot(normal, halfDir), 0.0), 32.0 * (1.0 - roughness));
    
    // Iridescent Thin-Film Sheen
    float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
    vec3 irid = 0.5 + 0.5 * cos(6.28318 * (f + hueShift + vec3(0.0, 0.33, 0.67)));
    
    vec3 chromeBase = vec3(f);
    vec3 col = mix(chromeBase, irid, fresnel * 0.8);
    col += spec * metalness * glowIntensity;
    col += ndotl * 0.2;
    
    // Audio reactivity boost
    col += vec3(audioBass * 0.15);
    
    gl_FragColor = vec4(col, 1.0);
}

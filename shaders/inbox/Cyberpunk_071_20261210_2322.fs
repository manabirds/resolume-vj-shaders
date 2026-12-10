/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    },
    {
      "NAME": "accentColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.0, 0.5, 1.0]
    }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.8 + phase * 2.0;
    
    vec2 p = uv * zoom;
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float audioBoost = 1.0 + audioBass * 0.8;
    
    // Neon Tunnel Gates
    vec3 col = vec3(0.0);
    for(float i = 0.0; i < 5.0; i++) {
        float z = mod(i * 0.4 - t * 0.5, 2.0);
        float sz = 0.8 / (z + 0.1);
        vec2 gp = p * sz;
        
        // Hexagon distance
        vec2 q = abs(gp);
        float d = max(q.x * 0.866025 + q.y * 0.5, q.y) - sz * 0.4;
        
        float intensity = smoothstep(0.05, 0.0, abs(d)) / (z + 0.2);
        intensity *= (1.0 + audioBass * 1.5);
        
        vec3 colAdd = mix(primaryColor.rgb, accentColor.rgb, sin(i + t) * 0.5 + 0.5);
        col += colAdd * intensity * 0.4 * glowIntensity;
    }
    
    // Symmetric laser rays
    float rays = sin(a * 8.0 + t * 3.0) * cos(a * 4.0 - t);
    float rayMask = smoothstep(0.2, 0.9, abs(rays)) / (r + 0.2);
    col += accentColor.rgb * rayMask * 0.3 * (0.5 + audioMed * 0.5);
    
    // Center core glow
    col += primaryColor.rgb * (0.1 / (r + 0.05)) * glowIntensity * audioBoost;
    
    vec3 finalColor = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}

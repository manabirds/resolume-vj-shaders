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
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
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
      "DEFAULT": [1.0, 0.0, 0.6, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    
    vec2 p = uv * scale;
    float r = length(p);
    float a = atan(p.y, p.x);
    
    vec3 col = vec3(0.0);
    float audioBoost = 1.0 + audioBass * 0.8;
    
    for (float i = 0.0; i < 5.0; i++) {
        float z = mod(i * 1.2 - t * 2.0, 6.0);
        float size = 0.2 + z * 0.4;
        float d = abs(sdHexagon(p, size));
        float glow = 0.015 / (d * d + 0.001);
        
        vec3 layerCol = mix(primaryColor.rgb, accentColor.rgb, mod(i * 0.25 + hueShift, 1.0));
        col += layerCol * glow * smoothstep(6.0, 0.0, z) * (0.5 + 0.5 * audioBoost);
    }
    
    // Laser beams
    float rays = abs(sin(a * 8.0 + t * 4.0));
    col += accentColor.rgb * pow(rays, 10.0) * (0.3 + 0.7 * audioMed) / (r + 0.2);
    
    col *= glowIntensity;
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

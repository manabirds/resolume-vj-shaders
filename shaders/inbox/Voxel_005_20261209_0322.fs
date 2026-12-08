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
      "DEFAULT": 8.0,
      "MIN": 2.0,
      "MAX": 20.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    },
    {
      "NAME": "secondaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.1, 0.6, 1.0]
    }
  ]
}*/

vec3 getNeon(float h) {
    vec3 c = mix(primaryColor.rgb, secondaryColor.rgb, clamp(h, 0.0, 1.0));
    return c;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.5;
    
    // Isometric projection coordinates
    vec2 p = uv * scale;
    p.y += t * 1.5;
    
    // Hexagonal / Isometric grid skew
    vec2 st = vec2(p.x * 1.1547, p.y - p.x * 0.57735);
    vec2 id = floor(st);
    vec2 f = fract(st);
    
    // Wave height based on grid position and time + audio
    float wave = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t);
    float audioBoost = audioBass * 1.5;
    float h = wave * (0.8 + audioBoost);
    
    // 2.5D Cube faces simulation
    float distToEdge = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
    
    vec3 col = vec3(0.02, 0.02, 0.03);
    
    // Edge glow
    float edge = smoothstep(0.05, 0.0, distToEdge);
    
    float colorMix = fract(id.x * 0.1 + id.y * 0.1 + hueShift + t * 0.1);
    vec3 neon = getNeon(colorMix);
    
    // Shading per face
    float shade = 0.5 + 0.5 * h;
    vec3 cubeCol = mix(vec3(0.05), neon * shade, edge + 0.2);
    
    // Combine with background
    col += cubeCol * glow;
    
    // Vignette
    col *= 1.0 - dot(uv, uv) * 0.5;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
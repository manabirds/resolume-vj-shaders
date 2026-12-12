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
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "specularGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "laserColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 1.0, 0.8, 1.0]
    }
  ],
  "DESCRIPTION": "Techno Industrial 2.5D SDF visual"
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
    
    // Safe center framing (length(uv) < 0.3 is clean)
    float r = length(uv);
    
    vec2 pGrid = uv * density;
    pGrid *= rot(t * 0.25);
    
    vec2 q = fract(pGrid) - 0.5;
    vec2 id = floor(pGrid);
    
    float d = min(abs(q.x), abs(q.y));
    float box = max(abs(q.x), abs(q.y));
    
    float structure = smoothstep(0.45, 0.48, box) - smoothstep(0.35, 0.38, box);
    float truss = smoothstep(0.1, 0.02, d);
    
    // Orbiting light effect
    vec2 lightPos = vec2(sin(t), cos(t)) * 0.5;
    float distLight = length(uv - lightPos);
    float specular = 1.0 / (distLight * distLight * 4.0 + 0.5);
    
    // Industrial metal surface normal simulation
    float surfaceBump = sin(id.x * 3.0 + id.y * 2.0 + t) * 0.5 + 0.5;
    
    vec3 metalCol = hsv2rgb(vec3(hueShift + surfaceBump * 0.1, 0.2, 0.3 + surfaceBump * 0.3));
    vec3 accent = laserColor.rgb * (truss + audioBass * 1.5);
    
    vec3 col = metalCol * structure * (specular * specularGlow + 0.2);
    col += accent * smoothstep(0.6, 0.1, r);
    
    // Center safe framing blackout
    float centerMask = smoothstep(0.15, 0.35, r);
    col *= centerMask;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}

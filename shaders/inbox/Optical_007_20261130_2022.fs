/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "frequency",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "moireScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "lissajousRatio",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.1,
      "MAX": 1.2
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rotate2D(float angle) {
    float s = sin(angle);
    float c = cos(angle);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.5;
    
    // Kinetic Lissajous Center Offset
    vec2 lissajous = vec2(
        sin(t * 1.3) * 0.25,
        cos(t * 1.3 * lissajousRatio) * 0.25
    );
    
    // Dual Rotating Layer Setup
    vec2 p1 = rotate2D(t * 0.2) * (st - lissajous);
    vec2 p2 = rotate2D(-t * 0.35) * (st + lissajous * 0.5);
    
    // Moire interference pattern generation
    float d1 = length(p1) * moireScale;
    float d2 = length(p2) * moireScale;
    
    float wave1 = sin(d1 * frequency - t * 2.0) + cos(p1.x * frequency * 0.5);
    float wave2 = sin(d2 * frequency * 1.1 + t * 1.5) + sin(p2.y * frequency * 0.5);
    
    float moire = wave1 * wave2;
    float linePattern = smoothstep(0.02, 0.4, abs(sin(moire * 1.5)));
    
    // Fine Kinetic Stripes
    float stripes = sin((p1.x + p1.y) * frequency * 0.5 + t * 4.0);
    float opArt = mix(linePattern, stripes, 0.25);
    
    // Radial Falloff for Depth
    float dist = length(st);
    float vignette = smoothstep(0.85, 0.1, dist);
    
    // Glow and Color Assignment
    float intensity = pow(abs(opArt), 1.8) * glowIntensity;
    intensity *= vignette;
    
    vec3 color = hsv2rgb(vec3(fract(hueShift + dist * 0.4 + t * 0.1), 0.75, intensity));
    
    // Soft highlight compression & anti-whiteout dark background
    color = clamp(color, 0.0, 1.0);
    color = pow(color, vec3(1.2));
    
    gl_FragColor = vec4(color, 1.0);
}
/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vertical fluted ribbed glass refraction with iridescent liquid light gradients.",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRibs",
      "TYPE": "float",
      "DEFAULT": 24.0,
      "MIN": 4.0,
      "MAX": 64.0
    },
    {
      "NAME": "uRefraction",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.5
    },
    {
      "NAME": "uIridescence",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    float ribCoord = uv.x * uRibs;
    float ribLocal = fract(ribCoord) - 0.5;
    float normalX = ribLocal * 2.0;
    float depth = sqrt(clamp(1.0 - normalX * normalX, 0.0, 1.0));
    
    float audioBoost = shapeAudio(uAudioMid);
    float refOffset = normalX * (uRefraction + audioBoost * 0.1) * depth;
    float flowUV = uv.y + sin(t + uv.x * 4.0) * 0.15;
    
    float pattern = fract(ribCoord / uRibs + flowUV * 2.0 + cos(t) * 0.2);
    vec3 irid = cosinePalette(
        pattern * uIridescence + flowUV,
        vec3(0.5, 0.5, 0.5),
        vec3(0.5, 0.5, 0.5),
        vec3(1.0, 1.0, 1.0),
        vec3(0.0, 0.33, 0.67)
    );
    
    vec3 col = irid * primaryColor.rgb;
    col += vec3(pow(depth, 4.0) * 0.3);
    col = col / (col + vec3(1.0));
    
    gl_FragColor = vec4(col, 1.0);
}

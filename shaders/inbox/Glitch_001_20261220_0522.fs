/*{
  "ISFVSN": "2.0",
  "VSN": "1.0",
  "DESCRIPTION": "Dynamic RGB shift and neon cyber data-streams for Layer 4 Main Visual",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "uGlitchAmount",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHueShift",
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
float random(vec2 st) {
    return fract(sin(dot(st.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float loopProgress = mod(TIME * speed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    
    vec2 st = uv;
    float slice = floor(st.y * uScale + sin(t) * 2.0);
    float glitchOffset = (random(vec2(slice, floor(TIME * 5.0))) - 0.5) * uGlitchAmount * 0.2;
    
    if (random(vec2(floor(TIME * 2.0), slice)) > 0.7) {
        st.x += glitchOffset;
    }
    
    vec2 uvR = st + vec2(0.005 + uGlitchAmount * 0.01 * sin(t), 0.0);
    vec2 uvG = st;
    vec2 uvB = st - vec2(0.005 + uGlitchAmount * 0.01 * cos(t), 0.0);
    
    float streamR = step(0.8, fract(uvR.y * uScale * 2.0 - TIME * speed * 2.0 + random(vec2(floor(uvR.x * 20.0)))));
    float streamG = step(0.85, fract(uvG.y * uScale * 1.5 - TIME * speed * 3.0 + random(vec2(floor(uvG.x * 15.0)))));
    float streamB = step(0.8, fract(uvB.y * uScale * 2.5 - TIME * speed * 1.5 + random(vec2(floor(uvB.x * 25.0)))));
    
    float audioBoost = 1.0 + audioVolume * 0.5;
    
    vec3 col = vec3(0.0);
    col.r = streamR * primaryColor.r * (1.0 + abs(sin(t))) * audioBoost;
    col.g = streamG * primaryColor.g * (1.0 + abs(cos(t))) * audioBoost;
    col.b = streamB * primaryColor.b * (1.0 + abs(sin(t + 1.5))) * audioBoost;
    
    // Add scanlines and grid
    float grid = sin(st.x * 100.0) * sin(st.y * 100.0);
    col += vec3(grid * 0.05);
    
    vec3 shiftedCol = hsv2rgb(vec3(uHueShift + col.r * 0.1, 0.8, clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0)));
    
    gl_FragColor = vec4(mix(col, shiftedCol, 0.5), 1.0);
}
